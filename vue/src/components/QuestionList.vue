<template>
  <div>
    <div
      v-for="card of cardsByDeck"
      v-bind:key="card.id"
      class="card"
      style="width: 18rem"
    >
      <h2 class="card-title" v-if="!card.isFlipped">Question: {{ card.question }}</h2>
      <h4 class="card-text" v-if="card.isFlipped">Answer: {{ card.answer }}</h4>
      <button
        type="button"
        class="btn btn-primary"
        v-on:click="card.isFlipped = !card.isFlipped"
      >
        Flip
      </button>
    </div>
    <button
        type="button"
        class="btn btn-primary">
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
</style>