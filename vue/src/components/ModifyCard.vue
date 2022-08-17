<template>
  <form v-on:submit.prevent="submitChanges()">
    <div class="form-container">
      <h1 id="edit-card">Edit Card</h1>
      <div id="edit-card-form">
        <label for="question-area">Question</label>
        <textarea
          rows="3"
          maxlength="100"
          v-model="card.question"
          id="question-area"
          type="text-field"
          class="form-control"
          placeholder="Question"
          required
          autofocus
        />
        <label for="answer-area">Answer</label>
        <textarea
          rows="3"
          maxlength="150"
          v-model="card.answer"
          id="question-area"
          type="text"
          class="form-control"
          placeholder="Answer"
          required
          autofocus
        />
        <label for="keywords">Keywords</label>
        <textarea
          type="text"
          class="form-control"
          name="keywords"
          id="keywords"
          rows="3"
          maxlength="150"
          placeholder="keywords"
          v-model="card.keywords"
         
          autofocus
        />
      </div>
      <div class="submit">
        <input class="btn form-btn" type="submit" value="Submit" />
        <button class="btn form-btn" v-on:click="$router.push({name: 'getCardsByDeck', params:{id: $store.state.deck.deckID}})">Cancel</button>
      </div>
    </div>
  </form>
</template>

<script>
import CardService from "../services/CardService.js";
export default {
  data() {
    return {
      card: {
        answer: "",
        question: "",
        cardId: 0,
        deckID: 0,
        keywords: "",
      },
    };
  },
  methods: {
    submitChanges() {
      CardService.modifyCard(this.card)
      .then(() => {
        this.$router.push({name: 'getCardsByDeck', params: {id: this.card.deckID}})
      })
    }
  },
  created() {
    CardService.getCard(this.$route.params.id).then((response) => {
      if (response.status == 200) {
        this.card = response.data;
        this.card.cardId = parseInt(this.$route.params.id);
      }
    });
  },
};
</script>

<style>
/*
#QADiv {
  display: inline-flex;
  justify-content: space-around;
  width: 100vw;
}

.entry-area {
  display: inline-flex;
  flex-grow: 1;
  flex-direction: column;
  margin: 0px, 10rem, 0px, 10rem;
}
*/

.background {
  background-color: #fad397;
  height: 100%;
  overflow: hidden;
}

.form-container > h1 {
  text-align: center;
}

.form-control {
  margin-top: 0px;
}

label {
  margin-bottom: 0px;

}

.submit {
  text-align: center;
}

#edit-card{
  padding-top: 50px;
}

#edit-card-form{
  text-align: left;
}
</style>