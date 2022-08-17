<template>
  <div class="form-container">
    <form v-on:submit.prevent="submitDeck('name')">
      <div class="form">
        <h1 id="title">Add A Deck</h1>
        <input
          type="text"
          class="form-control"
          placeholder="Deck Name"
          maxlength="50"
          v-model="deck.DeckName"
          required
          autofocus
        />
        <input class="btn form-btn" id="submit" type="submit" value="Submit" />
        <button class="btn form-btn" v-on:click="$router.push({name: 'home'})">Cancel</button>
      </div>
    </form>
  </div>
</template>

<script>
import DeckService from "../services/DeckService.js";

export default {
  name: "CreateDeck",
  components: {},
  data() {
    return {
      deck: {
        DeckName: "",
      },
      invalidCredentials: false,
      networkError: false,
    };
  },
  methods: {
    submitDeck() {
      console.log(this.deck);
      DeckService.createDeck(this.deck).then((r) => {
        if (r.status == 201) {
          this.$router.push("home");
        }
      });
    },
  },
};
</script>

<style>
.form {
  text-align: center;
}
#submit {
  margin-bottom: 20px;
  margin-top: 20px;
}
#title {
  margin-bottom: 20px;
}
.form-control {
  margin-top: 20px;
  margin-bottom: 20px;
  text-align: center;
}
</style>