<template>
  <div>
    <div
      v-for="card of cardsByDeck"
      v-bind:key="card.id"
      class="card"
      style="width: 18rem"
    >
      <div class="card-body d-flex flex-column">
        <h2 class="card-title" v-if="!card.isFlipped">{{ card.question }}</h2>
        <h4 class="card-text" v-if="card.isFlipped">{{ card.answer }}</h4>
        <button
          type="button"
          class="btn btn-primary mt-auto"
          v-on:click="card.isFlipped = !card.isFlipped"
        >
          Flip
        </button>
        <button
          v-on:click="goToModifyCard(card.cardId)"
          class="btn btn-secondary mt-auto"
        >
          Edit Card
        </button>
      </div>
    </div>
    <button v-on:click="goToCreateCard()" type="button" class="btn btn-primary">
      Add a Question
    </button>
  </div>
</template>

<script>
import CardService from "../services/CardService.js";
export default {
  data() {
    return {
      cardsByDeck: [],
    };
  },
  methods: {
    goToCreateCard() {
      this.$router.push({ name: "addCard", params: { id: this.currentDeck } });
    },
    goToModifyCard(id) {
      this.$router.push({ name: "modifyCard", params: { id: id } });
    },
  },
  computed: {
    currentDeck() {
      return this.$route.params.id;
    },
  },
  created() {
    CardService.getCardsByDeck(this.$route.params.id).then((response) => {
      if (response.status == 200) {
        this.cardsByDeck = response.data;
      }
    });
  },
};
</script>
<style scoped>
.btn {
}
</style>